# Copilot Instructions

## User Preferences
- All newly created files must use a namespace exactly matching the project name; do not include folder names in namespaces.

## General Guidelines
- Create new tests only when the task explicitly requests them; otherwise validate changes using existing tests and builds without adding tests.
- Prefer removing obsolete view-model properties and simplifying related state after UI controls that used them are deleted.
- When validating that code changes have not broken existing behavior, do not run performance tests, including Tests.Keeper.StoragePerformanceTests.CompareTxtJsonAndCsvSaveLoadPerformance. Exclude performance tests from routine regression validation; run them only when explicitly requested.

## Input Handling
- For all user input of decimal numbers in Keeper2026, both in individual TextBoxes and editable DataGrid columns, apply the BankOffers approach: use FlexibleNumericTextBox with TwoWay binding for Value and UpdateSourceTrigger=PropertyChanged; support input with both comma and dot by normalizing to dot and parsing with InvariantCulture; filter input and paste, rejecting NaN/Infinity, and format the value on losing focus. For DataGrid, use a templated column with FlexibleNumericTextBox, avoiding reliance on a single StringFormat or standard conversion of a regular TextBox.

## Project-Specific Rules
- In Keeper2026 WPF forms, display all dates using `StringFormat='{}{0:d/MM/yyyy}'`.
- Forms in Keeper2026 without OxyPlot, integrated into the singleton MainMenuViewModel via the constructor, can be reopened normally; however, some forms with OxyPlot experience issues with reopening.
- For Keeper2026 utility-bill OCR parsing, retain partially recognized rows and months with at least one row; use a recurring service-name dictionary to correct 1–2 character OCR errors and infer consistent units by service. Printed text may be skewed relative to preprinted table borders.
- After parsing Keeper2026 OCR bills, create only missing monthly JSON files; preserve existing files on reparse. Monthly JSON stores the original JPEG SourceFile at the bill level, which is the original yyyyMM.jpeg filename, and has no Ready flag or completion locks. All months are editable, and JSON rows omit Period and SourceFile. The monthly editor uses vertical label/input footer rows, dates in labels, no diagnostic lists, selectable copyable cells, and service dropdown from saved bills and current edits.
- In Keeper2026's monthly OCR bill editor, autosave changed months when changing months or closing the form, with no manual save button. Invalid input or JSON write failures must prevent month changes and closing. All months are editable; numeric row sorting must work across month switches and the column total must be selectable/copyable.
- In Keeper2026's monthly bill editor, bulk row replacement (including RepeatMonth using BindableCollection.AddRange Reset) must retain row PropertyChanged subscriptions so column sums and dirty tracking update; removed rows must be unsubscribed.
- This solution uses trios of related classes, e.g., MoneyBackRules / MoneyBackRulesEf / MoneyBackRulesModel: the class in namespace KeeperDomain is used for working with text files, the class in namespace KeeperInfrastructure is used for storing the same data in the DB, and the class in namespace KeeperDataModels is used for displaying and editing data on forms (if only display is needed without editing, the KeeperDomain class may be used instead). If one of these files changes, the others must be updated accordingly, and when necessary also fix: the mapping between these classes, the functions for reading/writing text files, the DB-related code (the corresponding repository class), and the view files and view models.
- For KeeperDataModel JSON persistence, prefer direct data-model JSON in multiple files, grouping related objects such as cars and yearly mileages rather than a single file.
- In Keeper2026, OneMonthReadingsView and OneMonthReadingsViewModel must show all four utility meters (cold water, hot water, electricity, gas), loading/saving water via UtilityMeters and electricity/gas via their separate MinskElectricity/MinskGas tables.

## Database Scripts
- This solution does not use any migration mechanism (no EF Core migrations). When asked to create/prepare a database script, write the SQL script directly in the chat response so the user can copy it and apply it manually in SQLite Browser; do not create separate script files in the solution.
- When troubleshooting SQLite scripts in DB Browser for SQLite 3.13.1, do not assume a nested-transaction error means the user had pending edits; DB Browser can manage transactions internally. Prefer SAVEPOINT for scripts compatible with either transaction state.
