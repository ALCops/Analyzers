codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        [|SetterMode|]: Option "None","Allow deletion",Match;
        [|ArgumentMode|]: Option "None","Allow deletion",Match;
    begin
        this.SetMode := SetterMode;
        this.SetMode(ArgumentMode);
    end;

    procedure SetMode(Mode: Integer)
    begin
    end;
}
