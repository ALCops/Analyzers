report 50100 MyReport
{
    ProcessingOnly = true;

    requestpage
    {
        SourceTable = MyTable;
    }

    trigger OnPreReport()
    begin
        Rec.[|Get|]();
        Rec.[|FindFirst|];
    end;

    procedure MyProcedure()
    begin
        Rec.[|Get|]();
        Rec.[|FindFirst|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }
}
