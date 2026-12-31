codeunit 50100 MyCodeunit
{
    var
        MyHelper: Codeunit "Dep Codeunit";
        [|GlobalMode|]: Option "None","Allow deletion",Match;

    procedure MyProcedure()
    var
        MyHelper: Codeunit MyOwnHelper;
        [|LocalMode|]: Option "None","Allow deletion",Match;
    begin
        MyHelper.SetMode(LocalMode);
        MyHelper.SetMode(GlobalMode);
    end;
}

codeunit 50101 MyOwnHelper
{
    procedure SetMode(Mode: Integer)
    begin
    end;
}
