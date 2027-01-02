codeunit 50100 MyCodeunit
{
    procedure [|MyProcedure|]() // Cognitive Complexity: 14 (threshold >=15)
    var
        i: Integer;
        Numbers: List of [Integer];
    begin
        if true then                    // +1 (nesting = 0)
            if true then                // +2 (nesting = 1)
                if true then            // +3 (nesting = 2)
                    if true then        // +4 (nesting = 3)
                        i += 1;
        for i := 0 to 1 do begin        // +1 (nesting = 0)
            if true then                // +0 Guard Clause
                break;
        end;
        foreach i in Numbers do         // +1 (nesting = 0)
            if true then                // +0 Guard Clause
                break;
        while true do begin             // +1 (nesting = 0)
            if true then                // +0 Guard Clause
                Break;
            i += 1;
        end;
        repeat                          // +1 (nesting = 0)
            if true then                // +0 Guard Clause
                break;
        until true;
    end;
}
