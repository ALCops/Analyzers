table 50100 "Sales Line"
{
    fields
    {
        field(1; "Document No."; Code[20]) { }
        field(2; "Unit Price"; Decimal) { }
        field(3; "Old Price"; Decimal)
        {
            ObsoleteState = Pending;
            ObsoleteReason = 'Replaced';

            trigger OnValidate()
            begin
                Rec.[|"Unit Price"|] := 100;
            end;
        }
    }
}
