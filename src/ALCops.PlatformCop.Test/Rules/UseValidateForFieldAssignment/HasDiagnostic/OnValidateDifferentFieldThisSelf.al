table 50100 "Sales Line"
{
    fields
    {
        field(1; "Unit Price"; Decimal)
        {
            trigger OnValidate()
            begin
                this.[|"Line Amount"|] := "Unit Price";
            end;
        }
        field(2; "Line Amount"; Decimal) { }
    }
}
