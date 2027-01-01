table 50100 "Sales Line"
{
    fields
    {
        field(1; "Document No."; Code[20])
        {
            trigger OnValidate()
            begin
                [|Description|][1] := 'A';
            end;
        }
        field(2; Description; Text[100]) { }
    }
}
