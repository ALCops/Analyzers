codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyHelper: Codeunit MyHelper;
        [|NamedMode|]: Option "None","Allow deletion",Match;
        [|BareMode|]: Option "None","Allow deletion",Match;
    begin
        MyHelper.SetMode := NamedMode;
        SetMode := BareMode;
    end;

    procedure SetMode(Mode: Integer)
    begin
    end;
}

codeunit 50101 MyHelper
{
    procedure SetMode(Mode: Integer)
    begin
    end;
}
