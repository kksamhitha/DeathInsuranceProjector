# Death Insurance Projector Application

## Technology Stack

- ASP.NET Core MVC
- C#
- HTML
- CSS
- Bootstrap

## Features

- Monthly premium calculation
- Occupation based rating factor
- MVC architecture
- Validation handling
- Exception handling
- Clean layered structure

## Formula

Monthly Premium =
(Death Sum Insured * Rating Factor * Age) / 1000 / 12

## Assumptions

- All fields are mandatory
- Occupation factor is fixed
- Age entered is Age Next Birthday
- Occupation dropdown is static

## Design Pattern

- MVC Pattern
- Service Layer Pattern

## Edge Cases Handled

- Invalid occupation
- Empty fields
- Invalid age
- Invalid amount

## Future Enhancements

- Database Integration
- API Layer
- Authentication
- Unit Tests
- Dynamic Occupation Management

## Database table creation.
Open Package Manager Console:
- Add-Migration InitialCreate to initialze EF core migration.
- Update-Database