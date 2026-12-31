report 50100 MyReport
{
    ProcessingOnly = true;

    trigger OnPreReport()
    var
        [|SetterMode|]: Option "None","Allow deletion",Match;
        [|ArgumentMode|]: Option "None","Allow deletion",Match;
    begin
        CurrReport.Language := SetterMode;
        CurrReport.Language(ArgumentMode);
    end;
}
