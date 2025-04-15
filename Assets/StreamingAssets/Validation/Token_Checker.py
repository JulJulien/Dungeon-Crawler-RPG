from pathlib import Path
import csv
import re
import sys
import os

# ----------------------------------------------------------------------
# Improved debugging and file detection
# ----------------------------------------------------------------------
script_path = Path(__file__).resolve()
print(f"Script path: {script_path}")

# Look for the StreamingAssets folder
streaming_assets_path = script_path.parent.parent  # Go up two levels: Validation -> StreamingAssets
print(f"Looking for StreamingAssets at: {streaming_assets_path}")

if not streaming_assets_path.name == "StreamingAssets":
    print(f"Error: Expected '{streaming_assets_path}' to be named 'StreamingAssets'")
    streaming_assets_path = next((p for p in script_path.parents if p.name == "StreamingAssets"), None)
    if streaming_assets_path:
        print(f"Found StreamingAssets at: {streaming_assets_path}")
    else:
        print("Error: StreamingAssets folder not found in parent directories.")
        sys.exit(1)

# ----------------------------------------------------------------------
# Define valid tokens based on GameFlags.cs and DialogueManager.cs
# ----------------------------------------------------------------------
VALID_CONDITION_TOKENS = {
    "PLAYER_IS",
    "PLAYER_NOT",
    "JOINED",
    "DEFEATED",
    "RESOLVED",
    "HAS"
}

VALID_CHOICE_TOKENS = {
    "END",
    "CALL:JoinParty",
    "CALL:PacifyEnemy"
}

# ----------------------------------------------------------------------
# Helper functions
# ----------------------------------------------------------------------

def is_balanced_parentheses(s: str) -> bool:
    """Returns True if parentheses in s are balanced."""
    stack = []
    for char in s:
        if char == '(':
            stack.append(char)
        elif char == ')':
            if not stack:
                return False
            stack.pop()
    return len(stack) == 0

def split_top_level(expression: str, delimiter: str) -> list:
    """
    Splits expression by a top-level delimiter (e.g. '&' or '||'),
    ignoring occurrences inside parentheses.
    Returns a list of substrings.
    """
    parts = []
    bracket_depth = 0
    current = []
    i = 0
    while i < len(expression):
        char = expression[i]
        if char == '(':
            bracket_depth += 1
            current.append(char)
        elif char == ')':
            bracket_depth -= 1
            current.append(char)
        elif bracket_depth == 0 and expression.startswith(delimiter, i):
            parts.append(''.join(current).strip())
            current = []
            i += len(delimiter) - 1
        else:
            current.append(char)
        i += 1

    # Add the last segment
    if current:
        parts.append(''.join(current).strip())
    return parts

def validate_condition_expression(expr: str) -> list:
    """
    Validate a single sub-expression that may have leading ! or parentheses.
    Must eventually reduce to something like TOKEN:Value or be empty.
    Returns a list of error messages (empty if no errors).
    """
    errors = []
    original_expr = expr  # Keep for reference

    expr = expr.strip()
    # Strip leading negations
    while expr.startswith('!'):
        expr = expr[1:].strip()

    # Remove outer parentheses repeatedly if balanced
    while expr.startswith('(') and expr.endswith(')') and is_balanced_parentheses(expr):
        expr = expr[1:-1].strip()

    if not expr:
        # An entirely empty expression can be allowed (e.g. if user wrote just "!" then parentheses)
        return errors

    # At this point, the expression should be "TOKEN:Something"
    # But some users might include commas or extra text, so let's split on commas as well
    # We expect each comma-delimited part to be a valid token pattern or empty.
    segments = [seg.strip() for seg in expr.split(',') if seg.strip()]

    for seg in segments:
        # If still empty after splitting by comma, skip
        if not seg:
            continue

        parts = seg.split(':', 1)
        if len(parts) != 2:
            # If there's no colon or more than one colon missing, it's invalid
            errors.append(f"Invalid expression '{seg}' (missing or extra colon).")
            continue

        token, value = parts[0].strip(), parts[1].strip()
        
        # Check if the token is valid
        if token not in VALID_CONDITION_TOKENS:
            errors.append(f"Invalid condition token '{token}' in '{original_expr}'.")
        
        if not value:
            errors.append(f"No value after token '{token}' in '{original_expr}'.")
    return errors

def validate_condition_line(condition_line: str) -> list:
    """
    Validates an entire condition line, which can have multiple expressions joined
    by & / && or ||, possibly with parentheses. Returns list of errors.
    """
    errors = []
    line_stripped = condition_line.strip().strip(',')
    if not line_stripped:
        return errors  # Empty is allowed

    if not is_balanced_parentheses(line_stripped):
        errors.append(f"Unbalanced parentheses in condition '{condition_line}'.")
        return errors

    # Normalize && -> &
    normalized = line_stripped.replace("&&", "&")

    # Split top-level by '||'
    or_chunks = split_top_level(normalized, '||')
    for or_part in or_chunks:
        # Each or_part might have top-level '&'
        and_chunks = split_top_level(or_part, '&')
        for chunk in and_chunks:
            expr_errors = validate_condition_expression(chunk)
            errors.extend(expr_errors)

    return errors

def validate_choices_line(choices_line: str) -> list:
    """
    Validates a line of choices: multiple choices separated by ';'.
    Each choice has the form: some text$TOKEN (TOKEN in VALID_CHOICE_TOKENS).
    Returns list of errors.
    """
    errors = []
    line_stripped = choices_line.strip().strip(',')
    if not line_stripped:
        return errors  # If empty, it's allowed

    # Split by semicolon
    segments = [c.strip() for c in line_stripped.split(';') if c.strip()]
    for seg in segments:
        # Must contain exactly one '$'
        if '$' not in seg:
            errors.append(f"Choice '{seg}' is missing '$'.")
            continue

        left, right = seg.split('$', 1)
        left, right = left.strip(), right.strip()

        if not left:
            errors.append(f"Choice '{seg}' has no text before '$'.")
            continue

        # Check if the token is valid
        # Allow numeric values (they're dialogue IDs)
        if right.isdigit():
            # This is actually a valid dialogue ID reference, not an error
            continue

        if right not in VALID_CHOICE_TOKENS and not right.startswith("CALL:"):
            errors.append(f"Invalid choice token '{right}' in '{seg}'.")
            continue
            
        # Check if CALL: has a valid function name after it
        if right.startswith("CALL:"):
            function_name = right[5:]  # Get the part after "CALL:"
            valid_functions = ["JoinParty", "PacifyEnemy"]
            if function_name not in valid_functions:
                errors.append(f"Invalid CALL function '{function_name}' in '{seg}'.")

    return errors

# ----------------------------------------------------------------------
# Main CSV validation
# ----------------------------------------------------------------------
all_errors = []  # To store unique errors
processed_files = set()  # Track which files we've processed

# Function to process a CSV file
def process_csv_file(file_path, verbose=True):
    file_errors = []
    path_obj = Path(file_path)
    
    if path_obj in processed_files:
        return []  # Skip if already processed
        
    processed_files.add(path_obj)
    
    if verbose:
        print(f"Checking file: {path_obj}")
        
    if not path_obj.exists():
        if verbose:
            print(f"File not found: {file_path}")
        return []
        
    try:
        with open(file_path, 'r', newline='', encoding='utf-8') as csvfile:
            reader = csv.DictReader(csvfile)
            for line_number, row in enumerate(reader, start=2):
                # Pull fields; if they don't exist, default to empty
                condition_val = row.get("Condition", row.get("condition", ""))
                choices_val = row.get("Choices", row.get("choices", ""))
                
                # Validate conditions
                cond_errors = validate_condition_line(condition_val)
                for err_msg in cond_errors:
                    file_errors.append(f"{path_obj.name} [Line {line_number}, condition]: {err_msg}")
                
                # Validate choices
                choice_errors = validate_choices_line(choices_val)
                for err_msg in choice_errors:
                    file_errors.append(f"{path_obj.name} [Line {line_number}, choices]: {err_msg}")
    except Exception as e:
        if verbose:
            print(f"Error processing {file_path}: {e}")
    
    return file_errors

# Process dialogues.csv specifically
dialogues_csv = streaming_assets_path / "dialogues.csv"
all_errors.extend(process_csv_file(dialogues_csv))

# Process combat_dialogues.csv specifically
combat_dialogues_csv = streaming_assets_path / "combat_dialogues.csv"
all_errors.extend(process_csv_file(combat_dialogues_csv))

# Scan for any other CSV files we might have missed
for file_path in streaming_assets_path.glob("**/*.csv"):
    if file_path not in processed_files:
        all_errors.extend(process_csv_file(file_path))

# Remove duplicates while preserving order
unique_errors = []
seen = set()
for error in all_errors:
    if error not in seen:
        seen.add(error)
        unique_errors.append(error)

# ----------------------------------------------------------------------
# Final output
# ----------------------------------------------------------------------
if unique_errors:
    print("\n----- ERRORS FOUND -----")
    for error in unique_errors:
        print(f"\n{error}")
        
    print("\n----- SUMMARY -----")
    print(f"Found {len(unique_errors)} error(s) in the dialogue system CSV files.")
    print("Please fix these errors to ensure the dialogue system works correctly.")
else:
    print("\nAll tokens are valid! No errors found in the dialogue system.")
