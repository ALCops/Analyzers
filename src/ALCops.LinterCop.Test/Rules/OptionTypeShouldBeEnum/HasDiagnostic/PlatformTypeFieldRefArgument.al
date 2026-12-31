codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyFieldRef: FieldRef;
        [|Mode|]: Option "None","Allow deletion",Match;
    begin
        MyFieldRef.SetRange(Mode);
    end;
}
