table 50100 MyTable
{
    fields
    {
        field(1; "No."; Code[20]) { }
        field(2; Counter; Integer) { }
    }
}

interface IFoo
{
}

interface IBar
{
}

codeunit 50101 MyFoo implements IFoo
{
}

codeunit 50100 MyCodeunit
{
    // Known limitation: the call always runs and can write Result.
    procedure [|BuildUnderIs|]() Result: Record MyTable
    var
        IsBar: Boolean;
    begin
        IsBar := Factory(Result) is IBar;
    end;

    // Known limitation: the call always runs and can write Result.
    procedure [|BuildUnderAs|]() Result: Record MyTable
    var
        Bar: Interface IBar;
    begin
        Bar := Factory(Result) as IBar;
    end;

    local procedure Factory(var MyTable: Record MyTable) Foo: Interface IFoo
    var
        MyFoo: Codeunit MyFoo;
    begin
        MyTable."No." := 'A';
        Foo := MyFoo;
    end;
}
