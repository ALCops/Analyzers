codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyRecord: Record "Dep Table";
        [|SetterMode|]: Option "None","Allow deletion",Match;
        [|ArgumentMode|]: Option "None","Allow deletion",Match;
    begin
        MyRecord.FilterGroup := SetterMode;
        MyRecord.FilterGroup(ArgumentMode);
    end;
}
