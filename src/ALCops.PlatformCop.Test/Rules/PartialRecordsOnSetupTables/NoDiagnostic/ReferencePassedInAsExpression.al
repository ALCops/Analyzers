codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyReference: Record MyReference;
    begin
        [|MyReference.SetLoadFields(Description)|];
        MyReference.FindFirst();
        (GetInterface(MyReference) as IMyOtherInterface).DoWork();
    end;

    local procedure GetInterface(MyReference: Record MyReference): Interface IMyInterface
    begin
    end;
}

interface IMyInterface
{
    procedure DoWork();
}

interface IMyOtherInterface
{
    procedure DoWork();
}

table 50100 MyReference
{
    fields
    {
        field(1; "Code"; Code[10]) { }
        field(2; Description; Text[100]) { }
        field(3; Amount; Decimal) { }
    }

    keys
    {
        key(PK; "Code") { }
    }
}