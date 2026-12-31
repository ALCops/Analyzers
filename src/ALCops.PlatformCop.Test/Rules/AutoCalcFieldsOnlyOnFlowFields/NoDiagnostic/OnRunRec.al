codeunit 50100 MyCodeunit
{
    TableNo = MyTable;

    trigger OnRun()
    begin
        Rec.SetAutoCalcFields([|MyFlowField|], [|MyBlobField|]);
        Rec.SetAutoCalcFields([|Rec.MyFlowField|], [|Rec.MyBlobField|]);
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
        field(2; MyFlowField; Integer)
        {
            FieldClass = FlowField;
        }
        field(3; MyBlobField; Blob) { }
    }
}
