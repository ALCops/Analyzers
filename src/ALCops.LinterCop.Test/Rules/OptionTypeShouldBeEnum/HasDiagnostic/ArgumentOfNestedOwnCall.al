codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyHelper: Codeunit "Dep Codeunit";
        [|Mode|]: Option "None","Allow deletion",Match;
    begin
        MyHelper.SetMode(GetMode(Mode));
    end;

    local procedure GetMode(Mode: Integer): Integer
    begin
    end;
}
