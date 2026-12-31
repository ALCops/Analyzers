table 50100 Customer
{
    fields
    {
        field(1; "No."; Integer) { }
    }
}

codeunit 50100 MyCodeunit
{
    procedure MyProcedure([|Customer: Integer|]): Integer
    begin
        exit(Database::Customer);
    end;
}
