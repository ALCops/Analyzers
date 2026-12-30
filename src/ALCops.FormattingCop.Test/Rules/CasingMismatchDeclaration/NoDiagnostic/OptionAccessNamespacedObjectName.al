namespace MyPublisher.MyExtension.MyAppDomain;

codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        i: Integer;
    begin
        Codeunit.Run(Codeunit::[|MyPublisher|].[|MyExtension|].[|MyAppDomain|].[|MyCodeunit|]);
        i := Database::MyPublisher.[|MyExtension|].MyAppDomain.[|MyTable|];
        // The same text names a table and a page, which differ in casing.
        i := Database::MyPublisher.MyExtension.MyAppDomain.[|MyItem|];
        i := Page::MyPublisher.MyExtension.MyAppDomain.[|Myitem|];
    end;

    [EventSubscriber(ObjectType::Codeunit, Codeunit::[|MyPublisher|].MyExtension.MyAppDomain.[|MyEventPublisher|], OnScanned, '', false, false)]
    local procedure HandleOnScanned()
    begin
    end;
}

codeunit 50101 MyEventPublisher
{
    [IntegrationEvent(false, false)]
    procedure OnScanned()
    begin
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}

table 50101 MyItem
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}

page 50100 Myitem { }