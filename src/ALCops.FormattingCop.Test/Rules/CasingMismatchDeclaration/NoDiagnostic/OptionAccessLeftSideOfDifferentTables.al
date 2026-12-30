enum 50100 MyEnum
{
    value(0; Open) { }
}

table 50100 First
{
    fields
    {
        field(1; Kind; Enum MyEnum) { }
    }
}

table 50101 Second
{
    fields
    {
        field(1; kind; Enum MyEnum) { }
    }
}

codeunit 50100 MyCodeunit
{
    procedure MemberAccess(FirstRecord: Record First; SecondRecord: Record Second)
    begin
        // The field of the second table is wrongly cased on purpose: it must not decide the casing of the first one.
        FirstRecord.Kind := FirstRecord.[|Kind|]::Open;
        SecondRecord.kind := SecondRecord.Kind::Open;
    end;

    procedure WithStatements(FirstRecord: Record First; SecondRecord: Record Second)
    begin
        with FirstRecord do
            FirstRecord.Kind := [|Kind|]::Open;
        with SecondRecord do
            SecondRecord.kind := Kind::Open;
    end;
}