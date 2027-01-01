table 50100 "Sales Line"
{
    fields
    {
        field(1; "Document No."; Code[20]) { }
        field(2; Description; Text[100]) { }
    }
}

xmlport 50100 "Sales Line XmlPort"
{
    schema
    {
        textelement(Root)
        {
            tableelement(SalesLine; "Sales Line")
            {
                fieldelement(DocumentNo; SalesLine."Document No.") { }

                trigger OnBeforeInsertRecord()
                begin
                    SalesLine.[|Description|][1] := 'A';
                end;
            }
        }
    }
}
