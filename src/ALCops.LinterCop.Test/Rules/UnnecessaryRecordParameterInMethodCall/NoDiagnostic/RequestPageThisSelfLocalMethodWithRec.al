table 50100 MyTable
{
    fields
    {
        field(1; Name; Text[100]) { }
    }
}

report 50100 MyReport
{
    ProcessingOnly = true;

    requestpage
    {
        SourceTable = MyTable;

        local procedure MyPageProcedure(MyTableParam: Record MyTable)
        begin
        end;

        trigger OnOpenPage()
        begin
            this.MyPageProcedure([|Rec|]);
        end;
    }
}
