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
    [EventSubscriber(ObjectType::[|Codeunit|], [|Codeunit|]::[|MyCodeunit|], OnScanned, '', false, false)]
    local procedure HandleOnScanned()
    begin
    end;

    [EventSubscriber([|ObjectType|]::Table, [|Database|]::[|MyTable|], OnAfterInsertEvent, '', false, false)]
    local procedure HandleOnAfterInsert()
    begin
    end;

    [InherentPermissions([|PermissionObjectType|]::[|TableData|], Database::[|MyTable|], 'r')]
    local procedure MyProcedure()
    begin
    end;
}