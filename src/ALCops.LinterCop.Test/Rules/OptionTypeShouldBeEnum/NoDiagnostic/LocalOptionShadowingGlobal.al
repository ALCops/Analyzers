codeunit 50100 MyCodeunit
{
    var
        Mode: Option "None","Allow deletion",Match;

    procedure MyProcedure()
    var
        MyHelper: Codeunit "Dep Codeunit";
        [|Mode|]: Option "None","Allow deletion",Match;
    begin
        MyHelper.SetMode(Mode);
    end;
}
