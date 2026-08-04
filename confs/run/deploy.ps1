Remove-Item -Recurse "back/Credence.Application/bin","back/Credence.Application/obj" -ErrorAction SilentlyContinue
Remove-Item -Recurse "back/Credence.Domain/bin","back/Credence.Domain/obj" -ErrorAction SilentlyContinue
Remove-Item -Recurse "back/Credence.Infrastructure/bin","back/Credence.Infrastructure/obj" -ErrorAction SilentlyContinue
Remove-Item -Recurse "back/Credence.Api/bin","back/Credence.Api/obj" -ErrorAction SilentlyContinue

#copy whole folder
$keySSH = "$($env:USERPROFILE)\.ssh\id_ed25519"
$hostVps = "root@nostopti.vps-kinghost.net"

$command_1 = @"
rm -rf /home/marcus/dev/credence.old
mv /home/marcus/dev/credence /home/marcus/dev/credence.old

rm -rf /home/marcus/dev/credence.homo.old
mv /home/marcus/dev/credence.homo /home/marcus/dev/credence.homo.old
"@

$command_2 = @"
docker stop app-credence-prod app-credence-homo
docker rm app-credence-prod app-credence-homo

cd /home/marcus/dev/credence
docker compose up -d
"@

$command_3 = @"
rsync -avh /home/marcus/dev/credence/ /home/marcus/dev/credence.homo/
"@

ssh -i $keySSH $hostVps $command_1

scp -i $keySSH -r "D:\Projects\credence\back" "$($hostVps):/home/marcus/dev/credence"
ssh -i $keySSH $hostVps $command_2

ssh -i $keySSH $hostVps $command_3