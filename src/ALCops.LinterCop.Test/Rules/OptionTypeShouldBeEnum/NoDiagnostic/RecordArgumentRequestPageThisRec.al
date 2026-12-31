report 50100 MyReport
{
    ProcessingOnly = true;

    requestpage
    {
        SourceTable = "Dep Table";

        trigger OnOpenPage()
        var
            [|ProcMode|]: Option "None","Allow deletion",Match;
            [|FilterMode|]: Option "None","Allow deletion",Match;
        begin
            this.Rec.SetMode(ProcMode);
            this.Rec.SetRange(Mode, FilterMode);
        end;
    }
}
