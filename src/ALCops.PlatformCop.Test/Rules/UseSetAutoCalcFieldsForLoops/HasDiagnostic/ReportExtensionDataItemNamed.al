reportextension 50101 MyReportExt extends MyReport
{
    dataset
    {
        addlast(MyDataItem)
        {
            dataitem(MyAddedDataItem; MyTable)
            {
                trigger OnAfterGetRecord()
                begin
                    [|MyAddedDataItem.CalcFields(MyFlowField)|];
                end;
            }
        }
    }
}

report 50100 MyReport
{
    ProcessingOnly = true;

    dataset
    {
        dataitem(MyDataItem; MyTable)
        {
        }
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; Id; Integer) { }
        field(2; MyFlowField; Integer)
        {
            FieldClass = FlowField;
            CalcFormula = count(MyTable);
        }
    }

    keys
    {
        key(PK; Id) { Clustered = true; }
    }
}
