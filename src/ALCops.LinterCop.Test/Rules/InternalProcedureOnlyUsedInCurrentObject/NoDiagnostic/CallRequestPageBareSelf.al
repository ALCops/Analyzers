report 50100 MyReport
{
    ProcessingOnly = true;

    requestpage
    {
        SourceTable = MyTable;

        trigger OnOpenPage()
        begin
            MyProcedure();
        end;
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    internal procedure [|MyProcedure|]()
    begin
    end;
}
