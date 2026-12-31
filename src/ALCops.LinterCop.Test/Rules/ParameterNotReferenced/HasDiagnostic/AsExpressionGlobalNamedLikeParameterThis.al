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

    procedure MyProcedure([|Obj: Integer|])
    begin
        (this.Obj as IOther).DoWork();
    end;
}
