codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        Window: Dialog;
        [|Mode|]: Option "None","Allow deletion",Match;
    begin
        Window.Update(1, Mode);
    end;
}
