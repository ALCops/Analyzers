codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyRecord: Record MyTable;
    begin
        // Comment
        [|MyRecord.MyFlowField|] += 1;

        [|MyRecord.MyFlowField|] += 1; // Comment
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
    }
}
