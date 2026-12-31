codeunit 50100 MyCodeunit
{
    var
        [|ModeGlobal|]: Option "None","Allow deletion",Match;

    procedure MyProcedure()
    var
        MyHelper: Codeunit "Dep Codeunit";
        [|ModeLocal|]: Option "None","Allow deletion",Match;
    begin
        MyHelper.SetMode(ModeLocal);
        MyHelper.SetMode(ModeGlobal);
    end;
}
