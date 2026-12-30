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
    // Equal text would refer to a different event per subscriber: each one keeps the casing of its publisher.
    [EventSubscriber(ObjectType::Codeunit, Codeunit::FirstPublisher, [|OnScanned|], '', false, false)]
    local procedure HandleFirst()
    begin
    end;

    [EventSubscriber(ObjectType::Codeunit, Codeunit::SecondPublisher, [|Onscanned|], '', false, false)]
    local procedure HandleSecond()
    begin
    end;
}