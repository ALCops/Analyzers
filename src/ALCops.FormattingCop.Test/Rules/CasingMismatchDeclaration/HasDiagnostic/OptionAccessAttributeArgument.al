codeunit 50100 MyCodeunit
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

codeunit 50101 MySubscriber
{
    [EventSubscriber(ObjectType::[|codeunit|], [|codeunit|]::[|mycodeunit|], OnScanned, '', false, false)]
    local procedure HandleOnScanned()
    begin
    end;

    [EventSubscriber([|objecttype|]::Table, [|database|]::[|mytable|], OnAfterInsertEvent, '', false, false)]
    local procedure HandleOnAfterInsert()
    begin
    end;

    [InherentPermissions([|permissionobjecttype|]::[|tabledata|], Database::[|MYTABLE|], 'r')]
    local procedure MyProcedure()
    begin
    end;
}