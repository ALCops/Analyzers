table 50100 "Sales Line"
{
    fields
    {
        field(1; "Document No."; Code[20]) { }
        field(2; "Unit Price"; Decimal) { }
    }
}

xmlport 50100 "Sales Line XmlPort"
{
    schema
    {
        textelement(Root) { }
    }

    requestpage
    {
        SourceTable = "Sales Line";

        trigger OnOpenPage()
        begin
            Rec.[|"Unit Price"|] := 100;
        end;
    }
}
