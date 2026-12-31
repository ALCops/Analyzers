tableextension 50100 MyTableExtension extends "Dep Table"
{
    procedure MyProcedure()
    var
        [|SetterMode|]: Option "None","Allow deletion",Match;
    begin
        this.SetMode := SetterMode;
    end;
}
