codeunit 50100 MyCodeunit
{
    trigger OnRun()
    var
        IsHandled: Boolean;
    begin
        OnCodeunitRun(IsHandled);
    end;

    [IntegrationEvent(false, false)]
    local procedure OnCodeunitRun(var IsHandled: Boolean)
    begin
    end;
}

codeunit 50101 MySubscriber
{
    [EventSubscriber(ObjectType::Codeunit, Codeunit::MyCodeunit, OnCodeunitRun, '', false, false)]
    local procedure OnCodeunitRun_MyCodeunit(var IsHandled: Boolean)
    var
        i: Integer;
    begin
        for i := 1 to 2 do
            if IsHandled then
                exit;

        [|IsHandled := MyProcedure();|]

        while MyProcedure() do begin
            if IsHandled then
                exit;
        end;

        [|IsHandled := MyProcedure();|]
    end;

    local procedure MyProcedure(): Boolean;
    begin
    end;
}