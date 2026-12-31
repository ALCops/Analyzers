interface IMyInterface
{
    procedure DoWork();
}

interface IOther
{
    procedure DoWork();
}

codeunit 50100 MyCodeunit
{
    var
        Obj: Interface IMyInterface;

    procedure MyProcedure([|Obj: Integer|]): Boolean
    begin
        exit(this.Obj is IOther);
    end;
}
