# calc

A simple calculator implementation in Python that performs basic arithmetic operations.

## Features

- Addition
- Subtraction
- Multiplication
- Division (with zero-division protection)

## Usage

### Interactive Mode

Run the calculator interactively:

```bash
python calculator.py
```

This will start an interactive session where you can:
1. Select an operation (1-5)
2. Enter two numbers
3. Get the result
4. Continue with more calculations or exit

### As a Module

You can also import and use the calculator functions in your own Python code:

```python
from calculator import add, subtract, multiply, divide

# Perform calculations
result = add(5, 3)        # Returns 8
result = subtract(10, 4)  # Returns 6
result = multiply(3, 7)   # Returns 21
result = divide(15, 3)    # Returns 5.0
```

## Running Tests

Run the test suite to verify all operations work correctly:

```bash
python test_calculator.py
```

Or use unittest's discovery:

```bash
python -m unittest test_calculator.py
```

## Requirements

- Python 3.x

## License

This project is open source and available for anyone to use.