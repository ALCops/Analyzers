table 50100 "Sales Line"
{
    fields
    {
        field(1; "Document No."; Code[20]) { }
        field(2; "Unit Price"; Decimal) { }
    }
}

report 50100 "Sales Line Report"
{
    ProcessingOnly = true;

    requestpage
    {
        SourceTable = "Sales Line";

        layout
        {
            area(Content)
            {
                field(UnitPrice; Rec."Unit Price")
                {
                    trigger OnValidate()
                    begin
                        Rec.[|"Unit Price"|] := 100;
                        [|"Unit Price"|] := 100;
                    end;
                }
            }
        }
    }
}
