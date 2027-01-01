table 50100 "Sales Line"
{
    fields
    {
        field(1; Description; Text[100])
        {
            trigger OnValidate()
            begin
                [|Description|][1] := 'A';
                Rec.[|Description|][1] := 'A';
            end;
        }
    }
}
