codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyHelper: Codeunit "Dep Codeunit";
        [|ArgumentMode|]: Option "None","Allow deletion",Match;
        [|NestedMode|]: Option "None","Allow deletion",Match;
        [|SetterMode|]: Option "None","Allow deletion",Match;
    begin
        MyHelper.SetMode((ArgumentMode));
        MyHelper.SetMode(((NestedMode)));
        MyHelper.SetMode := (SetterMode);
    end;
}
