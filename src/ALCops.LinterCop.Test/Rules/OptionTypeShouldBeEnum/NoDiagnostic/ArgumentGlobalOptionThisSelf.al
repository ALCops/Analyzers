codeunit 50100 MyCodeunit
{
    var
        MyHelper: Codeunit "Dep Codeunit";
        [|GlobalMode|]: Option "None","Allow deletion",Match;

    procedure MyProcedure()
    begin
        this.MyHelper.SetMode(this.GlobalMode);
    end;
}
