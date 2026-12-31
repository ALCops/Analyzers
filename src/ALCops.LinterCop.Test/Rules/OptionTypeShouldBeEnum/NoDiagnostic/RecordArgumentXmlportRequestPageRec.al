xmlport 50100 MyXmlport
{
    schema
    {
        textelement(Root) { }
    }

    requestpage
    {
        SourceTable = "Dep Table";

        trigger OnOpenPage()
        var
            [|ProcMode|]: Option "None","Allow deletion",Match;
            [|FilterMode|]: Option "None","Allow deletion",Match;
        begin
            Rec.SetMode(ProcMode);
            Rec.SetRange(Mode, FilterMode);
        end;
    }
}
