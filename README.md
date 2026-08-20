# Calculator With Method Overloading

This project is a C# calculator that demonstrates method overloading, input parsing, and `List<double>`.

## How It Works

The user enters two or more numbers separated by spaces, for example:

```text
2.5 4 10
```

The program then:

1. Splits the input into separate values.
2. Parses each value as a `double`.
3. Stores the numbers in a `List<double>`.
4. Asks the user to choose an operation.
5. Calls the correct calculator overload.

When exactly two numbers are entered, the two-number overload is used:

```text
Add(double, double)
```

When more than two numbers are entered, the list overload is used:

```text
Add(List<double>)
```

The same overload pattern is used for subtraction, multiplication, and division.

## Pseudocode

```text
START

Display welcome message
Ask the user to enter numbers separated by spaces
Read the complete input line
Split the input into separate strings
Create an empty list of double values

FOR each string value
    Try to parse the value as a double
    IF parsing fails
        Display an error message
        STOP
    END IF

    Add the number to the list
END FOR

IF the list contains fewer than two numbers
    Display an error message
    STOP
END IF

Ask the user to choose an operation
Read the operation number

IF the list contains exactly two numbers
    Call the two-number overload
ELSE
    Call the List<double> overload
END IF

Display the result

END
```

## Flowchart

```mermaid
flowchart TD
    A([Start]) --> B[Display welcome message]
    B --> C[Read numbers separated by spaces]
    C --> D[Split input into separate values]
    D --> E[Create List double]
    E --> F{Can the value be parsed?}
    F -- No --> G[Display invalid number message]
    G --> Z([End])
    F -- Yes --> H[Add number to the list]
    H --> I{More values?}
    I -- Yes --> F
    I -- No --> J{At least two numbers?}
    J -- No --> K[Display minimum input message]
    K --> Z
    J -- Yes --> L[Read operation choice]
    L --> M{Which operation?}
    M -- Addition --> N{Exactly two numbers?}
    M -- Subtraction --> N
    M -- Multiplication --> N
    M -- Division --> N
    N -- Yes --> O[Call two-number overload]
    N -- No --> P[Call List double overload]
    O --> Q[Display result]
    P --> Q
    Q --> Z
```

## Overloads Used

Each operation has two methods with the same name but different parameter lists:

```text
Add(double, double)
Add(List<double>)
```

Because the parameter lists are different, C# can determine which method to call based on the arguments provided.

For division, the program checks for zero before dividing and displays an error if a divisor is zero.
