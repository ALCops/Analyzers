codeunit 50100 MyCodeunit
{
    procedure [|CountUp|]() Result: Integer
    begin
        for Result := 1 to 10 do;
    end;

    procedure [|CountUntil|](Limit: Integer) Result: Integer
    begin
        for Result := Limit downto 1 do
            if Result mod 7 = 0 then
                exit;
    end;
}
