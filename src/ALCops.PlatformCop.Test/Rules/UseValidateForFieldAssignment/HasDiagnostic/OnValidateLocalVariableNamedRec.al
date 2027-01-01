table 50100 "Sales Line"
{
    fields
    {
        field(1; "Unit Price"; Decimal)
        {
            trigger OnValidate()
            var
                Rec: Record "Sales Line";
            begin
                Rec.[|"Unit Price"|] := 100;
            end;
        }
    }
}
