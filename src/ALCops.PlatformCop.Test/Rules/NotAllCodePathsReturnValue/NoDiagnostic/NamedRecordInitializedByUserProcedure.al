table 50100 MyTable
{
    fields
    {
        field(1; "No."; Code[20]) { }
        field(2; Counter; Integer) { }
    }

    procedure MyProcedure()
    begin
    end;
}

codeunit 50100 MyCodeunit
{
    procedure [|Build|]() Result: Record MyTable
    begin
        Result.MyProcedure();
    end;
}
