codeunit 50100 MyCodeunit
{
    [TryFunction]
    procedure TryWork()
    var
        MyOtherCodeunit: Codeunit MyOtherCodeunit;
        MyRecord: Record MyTable;
    begin
        [|MyOtherCodeunit.MyProcedure()|];
        [|MyRecord.MyProcedure|];
    end;
}

codeunit 50101 MyOtherCodeunit
{
    procedure MyProcedure()
    begin
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
    end;
}
