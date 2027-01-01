codeunit 50100 MyCodeunit
{
    procedure Caller()
    begin
        this.MyProcedure();
    end;

    internal procedure [|MyProcedure|]()
    begin
    end;
}
