codeunit 50100 MyCodeunit
{
    var
        MyHelper: Codeunit "Dep Codeunit";

    procedure MyProcedure()
    var
        [|LocalMode|]: Option "None","Allow deletion",Match;
    begin
        MyHelper.SetMode(LocalMode);
    end;

    procedure MyOtherProcedure()
    var
        MyHelper: Codeunit MyOwnHelper;
    begin
        MyHelper.SetMode(1);
    end;
}

codeunit 50101 MyOwnHelper
{
    procedure SetMode(Mode: Integer)
    begin
    end;
}
