codeunit 50100 FirstPublisher
{
    [IntegrationEvent(false, false)]
    procedure OnScanned()
    begin
    end;
}

codeunit 50101 SecondPublisher
{
    [IntegrationEvent(false, false)]
    procedure Onscanned()
    begin
    end;
}

codeunit 50102 MySubscriber
{
    // Both arguments have the same text but name different events. Only the method scope keeps them apart, so
    // the subscribers are separate methods: in one group, both would get the casing of the last publisher.
    [EventSubscriber(ObjectType::Codeunit, Codeunit::FirstPublisher, OnScanned, '', false, false)]
    local procedure HandleFirst()
    begin
    end;

    [EventSubscriber(ObjectType::Codeunit, Codeunit::SecondPublisher, [|OnScanned|], '', false, false)]
    local procedure HandleSecond()
    begin
    end;
}