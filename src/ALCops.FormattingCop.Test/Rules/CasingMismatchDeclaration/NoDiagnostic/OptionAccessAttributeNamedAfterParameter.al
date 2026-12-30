codeunit 50100 MyPublisher
{
    [IntegrationEvent(false, false)]
    procedure OnScanned(objectType: Option Codeunit,Table)
    begin
    end;
}

codeunit 50101 MySubscriber
{
    [EventSubscriber([|ObjectType|]::[|Codeunit|], Codeunit::MyPublisher, OnScanned, '', false, false)]
    local procedure HandleOnScanned(objectType: Option Codeunit,Table)
    begin
        // This refers to the parameter and is wrongly cased on purpose: it must not decide the casing of the keyword.
        objectType := ObjectType::Table;
    end;
}