codeunit 50100 MyCodeunit
{
    TableNo = MyTable;

    trigger OnRun()
    begin
        // Comment
        [|Rec.MyFlowField|] := false;

        [|Rec.MyFlowField|] := false; // Comment
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
        field(2; MyFlowField; Boolean)
        {
            FieldClass = FlowField;
        }
    }
}
