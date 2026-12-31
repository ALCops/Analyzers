xmlport 50100 MyXmlport
{
    schema
    {
        textelement(Root) { }
    }

    requestpage
    {
        SourceTable = MyTable;

        trigger OnOpenPage()
        begin
            Rec.SetRange(MyField, [|'Standard'|]);
            Rec.SetStyle([|'Standard'|]);
            SetRange(MyField, [|'Standard'|]);
            SetStyle([|'Standard'|]);
            this.Rec.SetRange(MyField, [|'Standard'|]);
            this.Rec.SetStyle([|'Standard'|]);
        end;
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Text[50]) { }
    }

    procedure SetStyle(NewStyle: Text)
    begin
    end;
}
