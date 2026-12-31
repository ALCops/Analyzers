codeunit 50100 MyCodeunit
{
    procedure MyProcedure([|Kind: Option Open,Closed|]): Integer
    begin
        exit(Kind::Closed);
    end;
}
