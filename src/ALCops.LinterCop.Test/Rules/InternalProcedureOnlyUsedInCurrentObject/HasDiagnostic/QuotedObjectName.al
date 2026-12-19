codeunit 50100 "My Codeunit"
{
    procedure Caller()
    begin
        MyProcedure();
        "My Procedure"();
    end;

    internal procedure [|MyProcedure|]()
    begin
    end;

    internal procedure [|"My Procedure"|]()
    begin
    end;
}
