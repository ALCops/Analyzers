namespace MyPublisher.MyExtension.MyAppDomain;

codeunit 50000 MyCodeunit
{
    procedure DoSomething()
    var
        MyRecord: Record MyPublisher.MyExtension.MyAppDomain.MyTable;
    begin
        [|MyRecord.FindFirst();|]
        [|MyRecord.Insert();|]
        [|MyRecord.Modify();|]
        [|MyRecord.Delete();|]
    end;
}

table 50000 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
