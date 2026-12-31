table 50100 MyTable
{
    fields
    {
        field(1; Name; Text[100]) { }
    }

    procedure MyProcedure(MyTableParam: Record MyTable)
    begin
    end;
}

report 50100 MyReport
{
    ProcessingOnly = true;

    dataset
    {
        dataitem(Outer; MyTable)
        {
            dataitem(Inner; MyTable)
            {
                trigger OnAfterGetRecord()
                begin
                    MyProcedure([|Outer|]);
                end;
            }
        }
    }
}
