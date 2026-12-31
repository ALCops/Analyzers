table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
        field(2; MyFlowField; Text[50])
        {
            FieldClass = FlowField;
        }
    }

    procedure MyProcedure()
    begin
        // Comment
        [|Rec.MyFlowField[1]|] := 'A';

        [|MyFlowField[1]|] := 'A'; // Comment
    end;
}
